const express = require('express');
const app = express();
const PORT = 3000;

// Middleware to parse JSON
app.use(express.json());

// Placeholder for game state
let gameState = {
  board: Array(3).fill(null).map(() => Array(3).fill(null)),
  currentPlayer: 'X',
  mode: 'Player vs Player',
};

// Helper to check for win or draw
const checkGameStatus = (board) => {
  // Check rows, columns and diagonals for a winner
  const lines = [
    // Rows
    ...board,
    // Columns
    ...board[0].map((_, idx) => board.map(row => row[idx])),
    // Diagonals
    [board[0][0], board[1][1], board[2][2]],
    [board[2][0], board[1][1], board[0][2]],
  ];

  for (let line of lines) {
    if (line.every(cell => cell === 'X')) return 'X';
    if (line.every(cell => cell === 'O')) return 'O';
  }

  // Check for draw
  if (board.every(row => row.every(cell => cell !== null))) return 'Draw';

  // Game ongoing
  return null;
};

// Endpoint to make a move
app.post('/api/move', (req, res) => {
  const { row, col } = req.body;
  if (!Number.isInteger(row) || !Number.isInteger(col) || row < 0 || row > 2 || col < 0 || col > 2) {
    return res.status(400).json({ error: 'Invalid move parameters' });
  }
  
  const { board, currentPlayer } = gameState;

  if (board[row][col] !== null) {
    return res.status(400).json({ error: 'Cell already occupied' });
  }

  board[row][col] = currentPlayer;
  const winner = checkGameStatus(board);

  gameState.currentPlayer = winner === null ? (currentPlayer === 'X' ? 'O' : 'X') : null;

  return res.status(200).json({ board, winner, nextPlayer: gameState.currentPlayer });
});

// Reset Game
app.post('/api/reset', (_, res) => {
  gameState = {
    board: Array(3).fill(null).map(() => Array(3).fill(null)),
    currentPlayer: 'X',
    mode: gameState.mode,
  };
  res.status(200).json(gameState);
});

// Select game mode
app.post('/api/mode', (req, res) => {
  const { mode } = req.body;
  if (mode !== 'Player vs Player' && mode !== 'Player vs Computer') {
    return res.status(400).json({ error: 'Invalid game mode' });
  }
  gameState.mode = mode;
  res.status(200).json(gameState);
});

// Start server
app.listen(PORT, () => {
  console.log(`Server running on http://localhost:${PORT}`);
});
