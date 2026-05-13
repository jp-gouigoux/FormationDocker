FROM ubuntu:latest
ARG HBS_DEFAULT=1
COPY heartbeat.sh .
RUN chmod +x heartbeat.sh
ENV HEARTBEATSTEP ${HBS_DEFAULT}
ENTRYPOINT ["./heartbeat.sh"]
CMD ["coucou"]
