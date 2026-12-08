import { BookOpen } from 'lucide-react';
import { useFavoriteBooks } from '../hooks/usePortfolio';
import { useLocale } from '../i18n/LocaleProvider';
import { ContentImage, Prose, QueryPanel } from '../components/ui';
import { Seo } from '../components/Seo';

export default function FavoriteBooksPage() {
  const query = useFavoriteBooks();
  const { t } = useLocale();
  return (
    <>
      <Seo page="books" />
      <header className="page-header">
        <h1>{t('books')}</h1>
        <p>{t('booksIntro')}</p>
      </header>
      <QueryPanel query={query} empty={!query.data?.length} emptyText={t('booksEmpty')}>
        <div className="books-grid">
          {query.data?.map((book) => (
            <article className="card book-card" key={book.id}>
              <div className="book-cover">
                <ContentImage
                  src={book.coverImageUrl}
                  alt={book.title}
                  fallback={<BookOpen size={64} aria-hidden="true" />}
                />
              </div>
              <div className="book-copy">
                <h2>{book.title}</h2>
                {book.author && <p>{book.author}</p>}
                {book.notes && <Prose>{book.notes}</Prose>}
              </div>
            </article>
          ))}
        </div>
      </QueryPanel>
    </>
  );
}
