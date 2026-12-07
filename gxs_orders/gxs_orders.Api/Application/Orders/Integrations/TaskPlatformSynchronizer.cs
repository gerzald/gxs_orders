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

    public TaskPlatformSynchronizer(ITaskPlatformListRepository taskPlatformListRepository, ITaskPlatformClient client, IOrderRepository orderRepository)
    {
        _taskPlatformListRepository = taskPlatformListRepository;
        _client = client;
        _orderRepository = orderRepository;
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
                BuildDescription(detailedOrder));
            string key = transaction.IdempotencyKey.ToString();

            if (hasTask)
                await _client.UpdateTaskAsync(order.TaskId!, request, key, cancellationToken);
            else
                await _client.CreateTaskAsync(request, key, cancellationToken);
        }
        catch (TaskPlatformException)
        {
        }
    }

    private static string BuildDescription(Order order)
    {
        List<string> sections = new();

        if (!string.IsNullOrWhiteSpace(order.Description))
            sections.Add(order.Description);

        if (order.OrderDetails.Count > 0)
        {
            List<string> lines = new() { "Detalle:" };
            foreach (OrderDetail detail in order.OrderDetails)
            {
                lines.Add(string.Empty);
                lines.Add($"Producto: {detail.Product?.Name}");
                lines.Add($"Cantidad: {detail.Quantity}");
                lines.Add($"Especificaciones: {DescribeSpecifications(detail.Product)}");
            }
            sections.Add(string.Join(Environment.NewLine, lines));
        }

        sections.Add($"Ver detalles en: {string.Format(OrderLinkFormat, order.Id)}");

        return string.Join(Environment.NewLine + Environment.NewLine, sections);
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
