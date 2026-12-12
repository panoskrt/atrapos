import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { ZlapiLink } from './ZlapiLink';

describe('ZlapiLink', () => {
  it('links to zlAPI in a new tab, with its logo', () => {
    const { container } = render(<ZlapiLink url="https://zlapi.onrender.com/" />);
    const link = screen.getByRole('link', { name: /zlAPI/ });
    expect(link).toHaveAttribute('href', 'https://zlapi.onrender.com/');
    expect(link).toHaveAttribute('target', '_blank');
    expect(link).toHaveAttribute('rel', 'noopener noreferrer');
    expect(container.querySelector('svg')).not.toBeNull();
  });

  it('renders nothing without a URL', () => {
    const { container } = render(<ZlapiLink url={null} />);
    expect(container).toBeEmptyDOMElement();
  });
});
