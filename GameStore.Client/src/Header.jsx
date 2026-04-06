import './Header.css';
import Logo from './assets/gamestore-logo.jpg';
import CartLogo from './assets/cart-logo.jpg';
import {NavLink} from 'react-router';

export function Header({cart}) {

  var quantity = 0;
  
  cart.forEach((cartItem) => {
    quantity += cartItem.quantity;
  });

  return(
    <div className="header">
      <NavLink to="/">
         <img className="logo" src={Logo} />
      </NavLink>
      <NavLink to="/cart">
        <div className="cart-quantity">{quantity}</div>
        <img className="cart-logo" src={CartLogo} />
      </NavLink>
    </div>
  )
}