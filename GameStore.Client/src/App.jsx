import './App.css'
import { HomePage } from './HomePage';
import { CheckoutPage } from './CheckoutPage';
import { Routes, Route } from 'react-router';
import { useState, useEffect } from 'react';
import axios from 'axios'; 

function App() {
  const [cart, setCart] = useState([]);

  const loadCart = async () => {
    const response = await axios.get('/api/cart/?expand=game');
    setCart(response.data)
  }

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    loadCart();
  }, []);

  return (
  <Routes>
    <Route index element={<HomePage cart={cart} loadCart={loadCart}/>} />
    <Route path="/cart" element={<CheckoutPage cart={cart} loadCart={loadCart}/>} />
  </Routes>
  )
}

export default App
