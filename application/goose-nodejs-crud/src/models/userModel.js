// Filename: src/models/userModel.js
const Joi = require('joi');
const { v4: uuidv4 } = require('uuid');

let users = [];

const userSchema = Joi.object({
  name: Joi.string().required(),
  email: Joi.string().email().required(),
});

const createUser = (data) => {
  const { error } = userSchema.validate(data);
  if (error) return { error: error.details[0].message };

  const newUser = { id: uuidv4(), ...data, createdAt: new Date(), updatedAt: new Date() };
  users.push(newUser);
  return newUser;
};

const getAllUsers = () => users;
const getUserById = (id) => users.find(user => user.id === id);
const updateUser = (id, data) => {
  const index = users.findIndex(user => user.id === id);
  if (index === -1) return null;

  const { error } = userSchema.validate(data);
  if (error) return { error: error.details[0].message };

  users[index] = { ...users[index], ...data, updatedAt: new Date() };
  return users[index];
};
const deleteUser = (id) => {
  const index = users.findIndex(user => user.id === id);
  if (index === -1) return false;
  users.splice(index, 1);
  return true;
};

module.exports = { createUser, getAllUsers, getUserById, updateUser, deleteUser };
