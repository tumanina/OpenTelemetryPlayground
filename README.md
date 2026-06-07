# OpenTelemetryPlayground

### How to run Jaeger locally from docker image

`docker run --name jaeger -p 13133:13133 -p 16686:16686 -p 4317:4317 -d --restart=unless-stopped jaegertracing/opentelemetry-all-in-one`

Jaeger UI: http://localhost:16686/search


### Tracing (Jaeger UI)

<img width="916" height="323" alt="image" src="https://github.com/user-attachments/assets/09c64780-7d75-4811-a723-bc90e68ea92a" />

<img width="958" height="321" alt="image" src="https://github.com/user-attachments/assets/c6b97742-0e10-4370-8eff-86fa2cc3ce8c" />
