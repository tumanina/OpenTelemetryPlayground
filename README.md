# OpenTelemetryPlayground

### How to run Jaeger locally from docker image

`docker run --name jaeger -p 13133:13133 -p 16686:16686 -p 4317:4317 -d --restart=unless-stopped jaegertracing/opentelemetry-all-in-one`

Jaeger UI: http://localhost:16686/search


### Tracing (Jaeger UI)

<img width="937" height="524" alt="image" src="https://github.com/user-attachments/assets/8be1e9ff-ae31-4316-9fe7-b1ce0fdcc046" />

<img width="942" height="442" alt="image" src="https://github.com/user-attachments/assets/0364fd16-c7d0-4a92-a1a0-a2669257670b" />
