# Running .NET Aspire Dashboard

This application exports OpenTelemetry metrics that can be visualized using the .NET Aspire Dashboard.

## Prerequisites

- Docker installed and running

## Running the Dashboard

Run the following command to start the Aspire Dashboard:

```bash
docker run -d --name aspire-dashboard \
  -p 18888:18888 \
  -p 4317:18889 \
  -e DOTNET_DASHBOARD_UNSECURED_ALLOW_ANONYMOUS=true \
  mcr.microsoft.com/dotnet/aspire-dashboard:latest
```

## Accessing the Dashboard

Once the dashboard is running, access it at:

**http://localhost:18888**

## Viewing Metrics

The dashboard will show:
- ASP.NET Core metrics (request duration, active requests, etc.)
- HTTP client metrics
- .NET runtime metrics (GC, thread pool, etc.)
- Authentication metrics (when authentication is configured)
- Memory pool metrics

## Stopping the Dashboard

```bash
docker stop aspire-dashboard
docker rm aspire-dashboard
```

## Troubleshooting

If the dashboard doesn't receive metrics:
1. Ensure Docker is running
2. Verify the ports 18888 and 4317 are not in use
3. Check that the application is running and generating traffic
4. The OTLP exporter endpoint in Program.cs should point to `http://localhost:4317`
