const userController = require('./userController');
const userModel = require('../models/userModel');

jest.mock('../models/userModel');

describe('userController', () => {
  let req, res;
  beforeEach(() => {
    req = { params: {}, body: {} };
    res = { status: jest.fn().mockReturnThis(), json: jest.fn(), sendStatus: jest.fn() };
  });

  test('createUser validation error', async () => {
    userModel.createUser.mockReturnValue({ error: 'x' });
    await userController.createUser(req, res);
    expect(res.status).toHaveBeenCalledWith(400);
  });

  test('createUser success', async () => {
    userModel.createUser.mockReturnValue({ id: '1' });
    await userController.createUser(req, res);
    expect(res.status).toHaveBeenCalledWith(201);
  });

  test('getAllUsers', async () => {
    userModel.getAllUsers.mockReturnValue([]);
    await userController.getAllUsers(req, res);
    expect(res.status).toHaveBeenCalledWith(200);
  });

  test('getUserById not found', async () => {
    userModel.getUserById.mockReturnValue(undefined);
    req.params.id='x';
    await userController.getUserById(req,res);
    expect(res.status).toHaveBeenCalledWith(404);
  });

  test('getUserById found', async () => {
    userModel.getUserById.mockReturnValue({id:'1'});
    req.params.id='1';
    await userController.getUserById(req,res);
    expect(res.status).toHaveBeenCalledWith(200);
  });

  test('updateUser not found', async () => {
    userModel.updateUser.mockReturnValue(null);
    req.params.id='x';
    await userController.updateUser(req,res);
    expect(res.status).toHaveBeenCalledWith(404);
  });

  test('updateUser validation error', async () => {
    userModel.updateUser.mockReturnValue({ error:'x' });
    req.params.id='1';
    await userController.updateUser(req,res);
    expect(res.status).toHaveBeenCalledWith(400);
  });

  test('updateUser success', async () => {
    userModel.updateUser.mockReturnValue({id:'1'});
    req.params.id='1';
    await userController.updateUser(req,res);
    expect(res.status).toHaveBeenCalledWith(200);
  });

  test('deleteUser not found', async () => {
    userModel.deleteUser.mockReturnValue(false);
    req.params.id='x';
    await userController.deleteUser(req,res);
    expect(res.status).toHaveBeenCalledWith(404);
  });

  test('deleteUser success', async () => {
    userModel.deleteUser.mockReturnValue(true);
    req.params.id='1';
    await userController.deleteUser(req,res);
    expect(res.sendStatus).toHaveBeenCalledWith(204);
  });
});
