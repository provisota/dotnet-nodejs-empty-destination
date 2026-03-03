import React from "react";
import ReactDOM from "react-dom";
import OrderDetails from "./OrderDetails";

const App = () => {
    return (
        <div>
            <OrderDetails orderId={1} />
        </div>
    );
};

ReactDOM.render(
    <React.StrictMode>
        <App />
    </React.StrictMode>,
    document.getElementById("root")
);
