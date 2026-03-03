import React, { useState } from 'react';

const UpdateOrderForm = ({ orderId, orderApi }) => {
    const [item, setItem] = useState('');
    const [quantity, setQuantity] = useState(1);
    const [message, setMessage] = useState(null);
    const [error, setError] = useState(null);

    const validateForm = () => {
        if (!item.trim()) {
            setError('Item cannot be empty.');
            return false;
        }

        if (quantity <= 0) {
            setError('Quantity must be a positive number.');
            return false;
        }

        return true;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        if (!validateForm()) {
            return;
        }

        setError(null);
        setMessage(null);

        try {
            await orderApi.updateOrder(orderId, { item, quantity });
            setMessage('Order updated successfully.');
        } catch (err) {
            setError('Failed to update order: ' + err.message);
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <div>
                <label htmlFor="item">Item</label>
                <input
                    type="text"
                    id="item"
                    value={item}
                    onChange={(e) => setItem(e.target.value)}
                />
            </div>
            <div>
                <label htmlFor="quantity">Quantity</label>
                <input
                    type="number"
                    id="quantity"
                    value={quantity}
                    onChange={(e) => setQuantity(Number(e.target.value))}
                />
            </div>
            {error && <p style={{ color: 'red' }}>{error}</p>}
            {message && <p style={{ color: 'green' }}>{message}</p>}
            <button type="submit">Update Order</button>
        </form>
    );
};

export default UpdateOrderForm;
