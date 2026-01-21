
import '../assets/app.css';

export const Layout: React.FC<{ children: React.ReactNode }> = ({ children }) => (
  <div className="container">
    <header className="header">Task Management</header>
    <main>{children}</main>
  </div>
);
