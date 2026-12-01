import { createContext, useContext, useEffect, useState } from 'react';
import api from '../services/api';
import { useAuth } from './AuthContext';

const CartContext = createContext(null);
const GUEST_CART_KEY = 'altshop_guest_cart';

export function CartProvider({ children }) {
  const { user } = useAuth();
  const [items, setItems] = useState([]);
  const [isOpen, setIsOpen] = useState(false);

  const loadGuestCart = () => {
    try {
      return JSON.parse(localStorage.getItem(GUEST_CART_KEY) || '[]');
    } catch {
      return [];
    }
  };

  const saveGuestCart = (nextItems) => {
    localStorage.setItem(GUEST_CART_KEY, JSON.stringify(nextItems));
    setItems(nextItems);
  };

  const fetchCart = async () => {
    if (!user) {
      setItems(loadGuestCart());
      return;
    }

    try {
      // Sincroniza itens que o visitante colocou no carrinho antes de fazer login
      const guestItems = loadGuestCart();
      if (guestItems.length > 0) {
        for (const item of guestItems) {
          try {
            await api.post('/cart/items', { courseId: item.courseId });
          } catch {
            // Ignora se já matriculado ou duplicado
          }
        }
        localStorage.removeItem(GUEST_CART_KEY);
      }

      const { data } = await api.get('/cart');
      setItems(data.items || []);
    } catch {
      setItems([]);
    }
  };

  useEffect(() => {
    fetchCart();
  }, [user]);

  const addToCart = async (course) => {
    const courseId = course.id || course.courseId;
    if (!user) {
      const current = loadGuestCart();
      if (!current.some((i) => i.courseId === courseId)) {
        saveGuestCart([
          ...current,
          {
            courseId,
            slug: course.slug,
            title: course.title,
            thumbnailUrl: course.thumbnailUrl,
            instructorName: course.instructorName,
            price: course.price,
            originalPrice: course.originalPrice,
          },
        ]);
      }
      setIsOpen(true);
      return;
    }

    const { data } = await api.post('/cart/items', { courseId });
    setItems(data.items || []);
    setIsOpen(true);
  };

  const removeFromCart = async (courseId) => {
    if (!user) {
      const next = loadGuestCart().filter((i) => i.courseId !== courseId);
      saveGuestCart(next);
      return;
    }

    const { data } = await api.delete(`/cart/items/${courseId}`);
    setItems(data.items || []);
  };

  const clearCart = async () => {
    if (!user) {
      saveGuestCart([]);
      return;
    }

    await api.delete('/cart');
    setItems([]);
  };

  const total = items.reduce((acc, item) => acc + Number(item.price || 0), 0);
  const hasCourse = (courseId) => items.some((i) => i.courseId === courseId);

  return (
    <CartContext.Provider
      value={{
        items,
        total,
        isOpen,
        setIsOpen,
        addToCart,
        removeFromCart,
        clearCart,
        fetchCart,
        hasCourse,
      }}
    >
      {children}
    </CartContext.Provider>
  );
}

export function useCart() {
  return useContext(CartContext);
}
