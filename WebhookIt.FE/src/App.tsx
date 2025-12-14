import {useNotifications} from "./useNotifications.tsx";

const NotificationsList = ({webhookId}: {webhookId: string}) => {
  const notifications = useNotifications(webhookId);

  return (
    <ul>{notifications.map(notification =>
      <li key={notification.id}>
        <p>Method: {notification.Method}</p>
        <p>Origin: {notification.origin}</p>
        <p>Body: {JSON.stringify(notification.Body)}</p>
      </li>
    )}</ul>
  );
}

function App() {
  const webhookId = crypto.randomUUID();

  return (
    <>
      <div>
        <h1>WEBHOOK IT</h1>
        <NotificationsList webhookId={webhookId}/>
      </div>

      <span/>

      <div>
        <h2>TEST IT</h2>
        <button
          onClick={(e) => {
            e.preventDefault();
            fetch(
              `https://localhost:7126/api/webhook/${webhookId}`,
              {
                method: "POST",
                body: JSON.stringify({
                  message: "hello-world"
                })
              }
            )
            .then(() => console.log("recieved response"))
            .catch(e => console.error("error", e));
          }}
        >
          try
        </button>
      </div>
    </>
  )
}

export default App
