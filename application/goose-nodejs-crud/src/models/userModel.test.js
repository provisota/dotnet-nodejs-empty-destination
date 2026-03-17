const userModel = require('./userModel');

describe('userModel', () => {
  beforeEach(() => {
    userModel.users = [];
  });

  test('createUser validation fails', () => {
    const res = userModel.createUser({});
    expect(res.error).toBeDefined();
  });

  test('createUser success', () => {
    const res = userModel.createUser({ name: 'A', email: 'a@test.com' });
    expect(res.id).toBeDefined();
    expect(userModel.users.length).toBe(1);
  });

  test('getAllUsers', () => {
    expect(userModel.getAllUsers()).toEqual([]);
    userModel.createUser({ name: 'A', email: 'a@test.com' });
    expect(userModel.getAllUsers().length).toBe(1);
  });

  test('getUserById', () => {
    const u = userModel.createUser({ name: 'A', email: 'a@test.com' });
    expect(userModel.getUserById(u.id)).toEqual(u);
    expect(userModel.getUserById('nope')).toBeUndefined();
  });

  test('updateUser scenarios', () => {
    expect(userModel.updateUser('x', {})).toBeNull();
    const u = userModel.createUser({ name: 'A', email: 'a@test.com' });
    expect(userModel.updateUser(u.id, {} ).error).toBeDefined();
    const updated = userModel.updateUser(u.id, { name: 'B', email: 'b@test.com' });
    expect(updated.name).toBe('B');
  });

  test('deleteUser', () => {
    const u = userModel.createUser({ name: 'A', email: 'a@test.com' });
    expect(userModel.deleteUser(u.id)).toBe(true);
    expect(userModel.users.length).toBe(0);
    expect(userModel.deleteUser('x')).toBe(false);
  });
});
