using Microsoft.VisualBasic;
using ParkingLotDesign.enums;

namespace ParkingLotDesign.model;

public class Ticket
{
    public string TicketId {get;set;}
    public DateTime EntryTime {get;set;}
    public Vehicle Vehicle {get;set;}
    public String FloorId {get;set;}
    public String SpotId {get;set;}
    public PaymentStatus PaymentStatus {get;set;} = PaymentStatus.PENDING;
}