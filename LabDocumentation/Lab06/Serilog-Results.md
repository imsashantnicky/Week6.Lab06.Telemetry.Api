# Lab 06 – Serilog Results

- Project: Week6.Lab06.Telemetry.Api
- .NET SDK: 10.0.402
- Serilog.AspNetCore version: 11.0.1
- Date: 2026-12-07

## Configuration

- Minimum level: Information (Debug suppressed)
- Console sink: Enabled
- File sink: Enabled
- Rolling interval: Daily
- Retained file count: 7
- Correlation ID header: X-Correlation-ID
- Log file: Logs/app-YYYYMMDD.log

## Endpoint tests

| Test | HTTP result | Log level | CorrelationId |
|---|---|---|---|
| Valid order | 201 Created | Information | lab06-order-001 |
| Invalid order | 400 Bad Request | Warning | lab06-order-001 |
| Health demo | 200 OK | Information (Debug suppressed) | lab06-order-health |
| Failure demo | 500 Internal Server Error | Error with exception | lab06-order-failure |

## Verified response and log values

- Valid order ID: 09790ed8-6a47-42b7-9b7b-443ffef9c0bd
- Valid order quantity: 2
- Valid order total: 2500
- The valid and invalid requests both returned `X-Correlation-ID: lab06-order-001`.
- The invalid quantity produced an `ArgumentOutOfRangeException` and Warning events.
- The failure demo produced an `InvalidOperationException` and an Error event.

## Reflection

- Why prefer structured properties to interpolated strings? Named properties preserve values as separate fields, so logs can be searched, filtered, grouped, and aggregated reliably.
- Why should sensitive data not be logged? Logs can be broadly retained or accessed, and logging secrets or unnecessary personal/payment data creates exposure and compliance risks.
- How does a correlation ID help investigation? It connects a request and every related event across the application and middleware, making the request's complete execution trace easier to find.
- Which level is suitable for a handled validation failure? Warning.
