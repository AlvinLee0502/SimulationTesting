Flowchart (high level)
======================
[Start] -> [Load Devices (mock DB)] -> [Display list]
   -> User actions:
     - Add Device -> Save to local list -> Log action
     - Edit Device -> Update list -> Log action
     - Delete Device -> Remove from list -> Log action
     - Toggle Status -> Update status -> Log action
   -> Simulation Timer -> Emit Telemetry -> Update device LastTelemetry -> Log

Connectivity failure:
  - Device goes Offline in simulator -> UI shows Offline -> logs "Offline"
  - Real world: retry/backoff, queue telemetry, flag for manual inspection
