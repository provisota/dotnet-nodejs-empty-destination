import React, { useState } from 'react';
import orderApi from '../api/orderApi';

const OrderUpdateForm = () => {
  const [item, setItem] = useState('');
  const [quantity, setQuantity] = useState('');
  const [message, setMessage] = useState(null);
  const [error, setError] = useState(null);

  const handleSubmit = async (e) => {
    e.preventDefault();

    // Input validation
    if (!item || !quantity || isNaN(parseInt(quantity)) || parseInt(quantity) <= 0) {
      setError('Please provide valid item and quantity. Quantity must be a positive number.');
      setMessage(null);
      return;
    }

    setError(null);
    try {
      // Call API to update order
      const response = await orderApi.updateOrder({ item, quantity: parseInt(quantity) });
      setMessage('Order updated successfully!');
    } catch (err) {
      setError('Failed to update order. Please try again.');
      setMessage(null);
    }
  };

  return (
    <div className="order-update-form">
      <h2>Update Order</h2>
      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="item">Item:</label>
          <input
            type="text"
            id="item"
            value={item}
            onChange={(e) => setItem(e.target.value)}
            required
          />
        </div>
        <div>
          <label htmlFor="quantity">Quantity:</label>
          <input
            type="number"
            id="quantity"
            value={quantity}
            onChange={(e) => setQuantity(e.target.value)}
            required
          />
        </div>
        <button type="submit">Update Order</button>
      </form>
      {message && <p className="success">{message}</p>}
      {error && <p className="error">{error}</p>}
    </div>
  );
};

export default OrderUpdateForm;
