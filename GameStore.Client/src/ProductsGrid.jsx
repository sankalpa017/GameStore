import {useState, useEffect} from 'react';
import {Game} from './Game'
import axios from 'axios';
import './ProductsGrid.css';

export function ProductsGrid({loadCart, cart}) {
  const [games, setGames] = useState([]);

  useEffect(() => {
    const getGames = async () => {
      const response = await axios.get('/api/games');
      setGames(response.data);
    }

    getGames();
  }, []);

  console.log(games);

  return(
    <div className="products-grid">
      {games.map((game) => {
        return <Game cart={cart} loadCart={loadCart} game={game} key={game.id}/>
      })}
    </div>
  )
}