// Reconstrução da seleção de índice de fInsertUser; não é emulação do firmware completo.
const assert = require('node:assert/strict');
function insert(db, id, corrected = false) {
  let index = 0;
  while (index < db.userCount && db.users[index] !== id) index++;
  const existing = index < db.userCount;
  if (!existing) index = corrected ? db.userCount : db.pointCount;
  db.users[index] = id;
  if (index === db.userCount) db.userCount++;
  return { index, userCount: db.userCount, visible: db.users.slice(0, db.userCount) };
}
function scenario(corrected) {
  const db = { userCount: 0, pointCount: 0, users: [] };
  return [insert(db, 'A100000001', corrected), insert(db, 'B200000002', corrected)];
}
const original = scenario(false), proposed = scenario(true);
assert.equal(original[0].index, 0);
assert.equal(original[1].index, 0);
assert.equal(original[1].userCount, 1);
assert.deepEqual(original[1].visible, ['B200000002']);
assert.equal(proposed[1].userCount, 2);
assert.deepEqual(proposed[1].visible, ['A100000001', 'B200000002']);
console.log(JSON.stringify({original, proposed, result:'PASS'}, null, 2));
