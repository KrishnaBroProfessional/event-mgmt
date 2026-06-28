namespace EventMgmt.Api.DTOs;

public record EventUpsertRequest(
    string Title,
    DateTime Date,
    string Location,
    string Description,
    int Capacity
);
