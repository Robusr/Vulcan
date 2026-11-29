# Vulcan Server — Docker deployment
# Build:  docker build -t vulcan-server .
# Run:    docker run --rm -p 5000:5000 --env-file .env vulcan-server

FROM python:3.11-slim

WORKDIR /app

ARG PIP_INDEX_URL=https://pypi.org/simple
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt -i "$PIP_INDEX_URL"

COPY . .

# Run as an unprivileged user; logs stay writable inside the app directory.
RUN useradd --create-home --uid 10001 vulcan \
    && chown -R vulcan:vulcan /app
USER vulcan

ENV HOST=0.0.0.0 \
    PORT=5000 \
    FLASK_ENV=production

EXPOSE 5000

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
  CMD python -c "import urllib.request; urllib.request.urlopen('http://127.0.0.1:5000/health', timeout=3)"

# The worker timeout must cover the upstream call plus an automatic repair.
CMD ["gunicorn", "--bind", "0.0.0.0:5000", "--workers", "2", "--timeout", "300", "--access-logfile", "-", "app:app"]
