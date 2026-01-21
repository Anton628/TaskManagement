
import { TaskProvider } from './context/taskContext';
import { Layout } from './components/layout';
import { TasksPage } from './pages/tasksPage';

const App = () => (
  <TaskProvider>
    <Layout>
      <TasksPage />
    </Layout>
  </TaskProvider>
);

export default App;
