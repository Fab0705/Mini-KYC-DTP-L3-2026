# PaddlePaddle publishes packages for Python 3.9 to 3.13 only.
FROM python:3.12-slim

RUN apt-get update \
    && apt-get install -y --no-install-recommends libgl1 libglib2.0-0 libgomp1 \
    && rm -rf /var/lib/apt/lists/*

RUN useradd --create-home app
WORKDIR /app

COPY requirements.txt .
RUN mkdir -p /home/app/.paddlex && chown app:app /home/app/.paddlex
RUN pip install --no-cache-dir -r requirements.txt

COPY app.py .
USER app

EXPOSE 8000
# Railway provides PORT; 8000 is the local default.
CMD ["sh", "-c", "uvicorn app:app --host 0.0.0.0 --port ${PORT:-8000}"]
