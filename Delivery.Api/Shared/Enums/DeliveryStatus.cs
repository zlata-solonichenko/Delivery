namespace Delivery.Api.Shared.Enums;

public enum DeliveryStatus
{
    New = 0,
    Confirmed = 1, //подтвердить
    Assembled = 2, //собран
    Delivering = 3, //в доставке
    Delivered = 4,
    Rejected = 99 //отказ
}