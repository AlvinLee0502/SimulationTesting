ERD (simple)
=============
Entities:
- Device (Id PK, Name, Type, Status, LastTelemetry)
- LogEntry (Timestamp, Message, DeviceId FK optional)

Example relationships:
- Device 1..* LogEntry (a device can produce many logs)
