import {useEffect, useState} from "react";
import {z} from "zod";

const notificationSchema = z.object({
  Method: z.string().nonempty(),
  Body:   z.string(), // TODO this should be an object
});

type Notification = {
  id: string,
  origin: string,
} & z.infer<typeof notificationSchema>;

export const useNotifications = (webhookId: string) => {
  const [notifications, setNotifications] = useState<Notification[]>([]);

  useEffect(() => {
    const eventSource = new EventSource(`https://localhost:7126/api/webhook/${webhookId}/subscribe`); // TODO mode to env
    eventSource.onmessage = (event) => {
      console.log("recieved SSE");
      const notification = notificationSchema.parse(JSON.parse(event.data));
      setNotifications(prevNotifications => [...prevNotifications, {
        id: crypto.randomUUID(),
        origin: event.origin, // TODO - this origin of from the BE, BE should store on the notification the origin of first request
        ...notification
      }]);
    }
    return () => eventSource.close()
  }, []);

	return notifications;
}
