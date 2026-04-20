import React, { useState } from 'react';

function CreateOrderForm() {
    const [formData, setFormData] = useState({ item: '', quantity: '' });
    const [errors, setErrors] = useState({});

    const validate = () => {
        let errors = {};
        if (!formData.item) {
            errors.item = 'Item is required';
        }
        if (!formData.quantity || isNaN(formData.quantity) || formData.quantity <= 0) {
            errors.quantity = 'Quantity must be a positive number';
        }
        setErrors(errors);
        return Object.keys(errors).length === 0;
    };

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData({ ...formData, [name]: value });
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        if (validate()) {
            console.log('Order Created:', formData);
            setFormData({ item: '', quantity: '' });
            setErrors({});
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <div>
                <label htmlFor="item">Item:</label>
                <input
                    type="text"
                    id="item"
                    name="item"
                    value={formData.item}
                    onChange={handleChange}
                />
                {errors.item && <span className="error">{errors.item}</span>}
            </div>
            <div>
                <label htmlFor="quantity">Quantity:</label>
                <input
                    type="number"
                    id="quantity"
                    name="quantity"
                    value={formData.quantity}
                    onChange={handleChange}
                />
                {errors.quantity && <span className="error">{errors.quantity}</span>}
            </div>
            <button type="submit">Create Order</button>
        </form>
    );
}

export default CreateOrderForm;
