using gxs_orders.Api.Application.Common.Integrations.TaskPlatform;
using System.Globalization;
using gxs_orders.Api.Domain.Entities.Orders;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Orders.Integrations;

public class TaskPlatformSynchronizer : ITaskPlatformSynchronizer
{
    private const string Platform = "Trello";
    private const string OrderLinkFormat = "https://miapp.orders.com/order/{0}";

    private readonly ITaskPlatformListRepository _taskPlatformListRepository;
    private readonly ITaskPlatformClient _client;
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<TaskPlatformSynchronizer> _logger;

    public TaskPlatformSynchronizer(ITaskPlatformListRepository taskPlatformListRepository, ITaskPlatformClient client, IOrderRepository orderRepository, ILogger<TaskPlatformSynchronizer> logger)
    {
        _taskPlatformListRepository = taskPlatformListRepository;
        _client = client;
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task SendAsync(Order order, OrderStatusTransaction transaction, CancellationToken cancellationToken = default)
    {
        bool hasTask = !string.IsNullOrEmpty(order.TaskId);
        if (!hasTask && transaction.Status != OrderStatus.Recibida)
            return;

        try
        {
            string? listId = await _taskPlatformListRepository.GetExternalListIdAsync(Platform, transaction.Status, cancellationToken);
            if (listId is null)
                return;

            Order detailedOrder = await _orderRepository.GetByIdAsync(order.Id, cancellationToken) ?? order;

            TaskPlatformRequest request = new(
                $"Orden {detailedOrder.Id} - {detailedOrder.Customer?.Name}",
                listId,
                BuildDescription(detailedOrder),
                ChecklistItems: hasTask ? null : BuildChecklistItems(detailedOrder));
            string key = transaction.IdempotencyKey.ToString();

            if (hasTask)
                await _client.UpdateTaskAsync(order.TaskId!, request, key, cancellationToken);
            else
                await _client.CreateTaskAsync(request, key, cancellationToken);
        }
        catch (TaskPlatformException ex)
        {
            _logger.LogWarning(ex,
                "No se pudo sincronizar la orden {OrderId} con la plataforma de tareas (estado {Status}, HTTP {StatusCode}, clave {IdempotencyKey}).",
                order.Id, transaction.Status, (int?)ex.StatusCode, transaction.IdempotencyKey);
        }
    }

    private static string BuildDescription(Order order)
    {
        List<string> sections = new();

        if (!string.IsNullOrWhiteSpace(order.Description))
            sections.Add(order.Description);

        sections.Add($"Ver detalles en: {string.Format(OrderLinkFormat, order.Id)}");

        return string.Join(Environment.NewLine + Environment.NewLine, sections);
    }

    private static List<string> BuildChecklistItems(Order order)
    {
        return order.OrderDetails
            .Select(detail =>
            {
                string specs = DescribeSpecifications(detail.Product);
                string item = $"{detail.Quantity} x {detail.Product?.Name}";
                return specs == "N/A" ? item : $"{item} ({specs})";
            })
            .ToList();
    }

    private static string DescribeSpecifications(Product? product)
    {
        return product switch
        {
            TShirt tShirt => $"Color: {tShirt.Color}, Size: {tShirt.Size}",
            Mug mug => $"Capacidad: {mug.CapacityMl} ml, Color: {mug.Color}",
            Poster poster => string.Create(
                CultureInfo.InvariantCulture,
                $"Alto: {poster.HeightCm} cm, Ancho: {poster.WidthCm} cm, Papel: {poster.Paper}"),
            _ => "N/A"
        };
    }
}
