const connection = new signalR.HubConnectionBuilder()
    .withUrl("/taskHub")
    .withAutomaticReconnect()
    .build();

connection.on("TaskCreated", task => {
    console.log("New task:", task);
});

async function startConnection() {
    try {
        await connection.start();
        console.log("SignalR Connected!");
    }
    catch (err) {
        console.error(err);
        setTimeout(startConnection, 5000);
    }
}

startConnection();