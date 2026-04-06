import Logo from './assets/gamestore-logo.jpg';
import './CheckoutPage.css';
import {NavLink, Link} from 'react-router';
import {CartItemDetails} from './CartItemDetails';

export function CheckoutPage({ cart, loadCart }) {

  var quantity = 0;
  
  cart.forEach((cartItem) => {
    quantity += cartItem.quantity;
  });

  return (
    <>
      <div className="checkout-header">
        <NavLink to='/'>
          <img className="logo" src={Logo} />
        </NavLink>
        <div className="checkout-title">
          Checkout
          <div>({quantity})</div>
        </div>
        <div></div>
      </div>
      <div className="checkout-body">
        {cart.length !== 0 
          ? <div className="order-summary">
              {cart.map((cartItem) => {
                return <CartItemDetails key={cartItem.id} cartItem={cartItem} loadCart={loadCart}/>
              })}
           </div>
          : <div className="empty-message-container">
              <div className="empty-message">Your cart is empty</div>
              <Link to="/">
                <button className="view-products-button">View Products</button>
              </Link>
            </div>
        }
      </div>
    </>
  )
}