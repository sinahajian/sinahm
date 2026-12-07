import { Component, type ReactNode } from 'react';

export class AppBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  state = { failed: false };
  static getDerivedStateFromError() {
    return { failed: true };
  }
  render() {
    return this.state.failed ? (
      <main className="fatal-error">
        <h1>Something went wrong.</h1>
        <p>
          Please reload to try again. Bitte laden Sie die Seite neu. لطفاً صفحه را دوباره بارگیری
          کنید.
        </p>
        <button className="button button-primary" onClick={() => window.location.reload()}>
          Reload / Neu laden / بارگیری دوباره
        </button>
      </main>
    ) : (
      this.props.children
    );
  }
}
