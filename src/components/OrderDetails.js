import React, { useState, useEffect } from 'react';
import { getOrderById } from '../api/orderApi';
import './OrderDetails.css'; // Assuming we're creating a style file here for basic styling

const OrderDetails = ({ orderId }) => {
    const [order, setOrder] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchOrderDetails = async () => {
            setLoading(true);
            setError(null);

            try {
                const orderData = await getOrderById(orderId);
                setOrder(orderData);
            } catch (err) {
                setError(err.message);
            } finally {
                setLoading(false);
            }
        };

        fetchOrderDetails();
    }, [orderId]);

    if (loading) {
        return <div className="spinner">Loading...</div>;
    }

    if (error) {
        return <div className="error">Error: {error}</div>;
    }

    return (
        <div className="order-details">
            <h2>Order Details</h2>
            <p><strong>Id:</strong> {order.id}</p>
            <p><strong>Item:</strong> {order.item}</p>
            <p><strong>Quantity:</strong> {order.quantity}</p>
        </div>
    );
};

export default OrderDetails;
