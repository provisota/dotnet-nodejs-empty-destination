import React from 'react';
import ReactDOM from 'react-dom/client';
import OrderDetails from './components/OrderDetails';

const rootElement = document.getElementById('root');
const root = ReactDOM.createRoot(rootElement);
root.render(<OrderDetails orderId={1} />);
