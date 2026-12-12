/** zlAPI's brand mark (its app icon), drawn inline so nothing is fetched from its site. */
export function ZlapiLogo({ size = 20, className }: { size?: number; className?: string }) {
  return (
    <svg viewBox="0 0 512 512" width={size} height={size} className={className} aria-hidden="true" focusable="false">
      <rect width="512" height="512" rx="96" fill="#155E4B" />
      <path d="M64 400 208 160l64 104 48-72 128 208z" fill="#F3F4F0" />
      <path d="M208 160l40 66-40-14-40 14z" fill="#B9D8C2" />
    </svg>
  );
}

/** Main-menu link to the companion zlAPI app, opening in a new tab. Renders nothing when no URL is configured. */
export function ZlapiLink({
  url,
  className,
  iconClassName,
  labelClassName,
}: {
  url: string | null | undefined;
  className?: string;
  iconClassName?: string;
  labelClassName?: string;
}) {
  if (!url) return null;
  return (
    <a href={url} target="_blank" rel="noopener noreferrer" className={className} title="Open zlAPI in a new tab">
      <ZlapiLogo className={iconClassName} />
      <span className={labelClassName}>zlAPI</span>
      <span className="visually-hidden"> (opens in a new tab)</span>
    </a>
  );
}

/** A card linking to zlAPI, for the login page. Renders nothing when no URL is configured. */
export function ZlapiCard({ url, className }: { url: string | null | undefined; className?: string }) {
  if (!url) return null;
  return (
    <a href={url} target="_blank" rel="noopener noreferrer" className={className}>
      <ZlapiLogo size={36} />
      <span>
        <strong>zlAPI</strong>
        <span>Is this hike a good idea? Route analysis, summit go / no-go and safety for the Greek mountains.</span>
      </span>
      <span className="visually-hidden"> (opens in a new tab)</span>
    </a>
  );
}
