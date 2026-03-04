import unittest
from unittest.mock import patch, AsyncMock
import sys
import os
import asyncio

# Adjust the path to include the implementation directory
sys.path.insert(0, os.path.abspath(os.path.join(os.path.dirname(__file__), '../')))
from orderApi import getOrderById, updateOrder

class TestOrderApi(unittest.TestCase):

    @patch('orderApi.axios')
    def test_getOrderById_valid_id(self, mock_axios):
        mock_response = AsyncMock()
        mock_response.data = {'id': 1, 'item': 'Book', 'quantity': 2}
        mock_axios.get = AsyncMock(return_value=mock_response)
        
        loop = asyncio.new_event_loop()
        asyncio.set_event_loop(loop)
        result = loop.run_until_complete(getOrderById(1))
        self.assertEqual(result, {'id': 1, 'item': 'Book', 'quantity': 2})

    @patch('orderApi.axios')
    def test_updateOrder_valid_data(self, mock_axios):
        mock_response = AsyncMock()
        mock_response.data = {'success': True}
        mock_axios.put = AsyncMock(return_value=mock_response)
        
        loop = asyncio.new_event_loop()
        asyncio.set_event_loop(loop)
        result = loop.run_until_complete(updateOrder(1, {'item': 'Pen', 'quantity': 5}))
        self.assertEqual(result, {'success': True})
      
if __name__ == "__main__":
    unittest.main()
