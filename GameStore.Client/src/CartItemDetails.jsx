import axios from 'axios';
import {useState} from 'react';

export function CartItemDetails({cartItem, loadCart}) {
  const [updating, setUpdating] = useState(false);
  const [quantity, setQuantity] = useState(cartItem.quantity);


  const deleteCart = async() => {
    await axios.delete(`/api/cart/${cartItem.id}`);

    await loadCart();
  }

  const updateCartQuantity = async() => {
    if (!updating)
    {
      setUpdating(true);
    }
    else{
      setUpdating(false);
      await axios.put('/api/cart?replace=true', {
        id: cartItem.id,
        quantity
      })

      await loadCart();
    }
  }

  return (
  <div className="cart-item">
    <div className="item-name">{cartItem.name}</div>
    <div className="quantity-box">
      <div className="quantity-value-container">
        Quantity: 
        <div className="quantity-value" style={{display: updating ? 'none' : 'inline-block'}}>
          {quantity}
        </div>
        <input type="number" 
          style={{display: updating ? 'inline-block' : 'none', width: '30px'}} 
          value={quantity} 
          onChange={(event) => {
            setQuantity(Number(event.target.value));
          }}
        />
      </div>
      <span className="update-link" onClick={updateCartQuantity}
        style={{display: updating ? 'none' : 'inline-block'}}
      >
        Update
      </span>
      <span className="save-link" onClick={updateCartQuantity}
        style={{display: updating ? 'inline-block' : 'none'}}
      >
        Save
      </span>
    </div>
    <span className="delete-link" onClick={deleteCart}>Delete</span>
  </div>
  )
}