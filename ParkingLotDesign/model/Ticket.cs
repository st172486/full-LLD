using Microsoft.VisualBasic;
using ParkingLotDesign.enums;

namespace ParkingLotDesign.model;

public class Ticket
{
    public string TicketId {get;set;}
    public DateAndTime EntryTime {get;set;}
    public Vehicle vehicle {get;set;}
    public String floorId {get;set;}
    public String spotId {get;set;}
    public PaymentStatus paymentStatus {get;set;} = PaymentStatus.PENDING;
}