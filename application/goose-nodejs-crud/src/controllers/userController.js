// Filename: src/controllers/userController.js
const userModel = require('../models/userModel');

const createUser = (req, res) => {
  const newUser = userModel.createUser(req.body);
  if (newUser.error) return res.status(400).json({ error: newUser.error });
  return res.status(201).json(newUser);
};

const getAllUsers = (req, res) => {
  const users = userModel.getAllUsers();
  return res.status(200).json(users);
};

const getUserById = (req, res) => {
  const user = userModel.getUserById(req.params.id);
  if (!user) return res.status(404).json({ error: 'User not found' });
  return res.status(200).json(user);
};

const updateUser = (req, res) => {
  const updatedUser = userModel.updateUser(req.params.id, req.body);
  if (!updatedUser) return res.status(404).json({ error: 'User not found' });
  if (updatedUser.error) return res.status(400).json({ error: updatedUser.error });
  return res.status(200).json(updatedUser);
};

const deleteUser = (req, res) => {
  const success = userModel.deleteUser(req.params.id);
  if (!success) return res.status(404).json({ error: 'User not found' });
  return res.status(204).send();
};

module.exports = { createUser, getAllUsers, getUserById, updateUser, deleteUser };
