import './HomePage.css';
import {Header} from './Header';
import {ProductsGrid} from './ProductsGrid';

export function HomePage({cart, loadCart}) {
  return(
    <>
      <Header cart={cart}/>
      <ProductsGrid loadCart={loadCart} cart={cart}/>
    </>
  )
}