FROM alpine:3.20

RUN apk add --no-cache sqlite

ENTRYPOINT ["sh", "-c", "if [ -f /data/pedidos.db ]; then echo 'pedidos.db already exists, skipping init.'; else sqlite3 /data/pedidos.db < /scripts/001_initial.sql; fi"]
