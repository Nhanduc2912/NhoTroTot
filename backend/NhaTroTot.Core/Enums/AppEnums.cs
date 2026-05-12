namespace NhaTroTot.Core.Enums;

public enum UserRole { Landlord, Tenant, SystemAdmin }
public enum RoomStatus { Available, Occupied, Maintenance }
public enum ContractStatus { Active, Expired, Terminated }
public enum InvoiceStatus { Unpaid, PartialPaid, Paid, Overdue }
public enum PaymentStatus { Pending, Success, Failed }
public enum TicketStatus { Open, InProgress, Resolved, Closed }
public enum TicketPriority { Low, Medium, High, Critical }
