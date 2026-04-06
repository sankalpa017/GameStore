import './Game.css';
import {useState, useRef} from 'react';
import axios from 'axios';

export function Game({ game, loadCart, cart }) {
  const [quantity, setQuantity] = useState(1);
  const [added, setAdded] = useState(false);
  const timeoutId = useRef(null);

  function changeQuantity(event) {
    setQuantity(Number(event.target.value));
  }

  const addToCart = async () => {

    const cartFound = cart.find((cartItem) => {
      return cartItem.gameId === game.id
    })

    if (cartFound) {
      await axios.put('api/cart', {
        id: cartFound.id,
        quantity
      })
    }
    else {
      await axios.post('/api/cart', {
        gameId: game.id,
        quantity
      });
    }

    await loadCart();

    setAdded(true);
    clearTimeout(timeoutId.current);
    timeoutId.current = setTimeout(() => {
      setAdded(false);
    }, 2000);
  }

  return(
    <div className="game">
        <div className="name">{game.name}</div>
        <div>Genre: {game.genre}</div>
        <div>Release: {game.releaseDate}</div>
        <div className="price">${game.price}</div>
        <div>
          Quantity: 
          <select value ={quantity} onChange={changeQuantity} className="quantity-selector" name="quantity">
            <option value="1">1</option>
            <option value="2">2</option>
            <option value="3">3</option>
            <option value="4">4</option>
            <option value="5">5</option>
            <option value="6">6</option>
            <option value="7">7</option>
            <option value="8">8</option>
            <option value="9">9</option>
            <option value="10">10</option>
          </select>
        </div>
        <div className="added-to-cart"
          style={{opacity: added ? 1 : 0}}
        >
          Added
        </div>
        <button className="add-to-cart-button"
          onClick={addToCart}
        >
          Add To Cart
        </button>
    </div>
  )
}