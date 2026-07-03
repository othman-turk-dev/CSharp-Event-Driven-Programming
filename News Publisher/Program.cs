public class Article : EventArgs
{

    public string Title { get; }
    public string Content { get; }
    public Article(string Title, string Content)
    {

        this.Title = Title;
        this.Content = Content;
    }
}
public class NewsPublisher
{

    public event EventHandler<Article> NewNewsPublishedEvent;
    public void PublishNews(string Title, string Content) => OnNewNewsPublishedEvent(new Article(Title, Content));
    protected virtual void OnNewNewsPublishedEvent(Article article) => NewNewsPublishedEvent?.Invoke(this, article);

}
public class NewsSubscriber
{

    public string Name { get; }
    public NewsSubscriber(string name) => Name = name;
    public void Subscribe(NewsPublisher newsPublisher) => newsPublisher.NewNewsPublishedEvent += HandleNewsPublished;
    public void UnSubscribe(NewsPublisher newsPublisher) => newsPublisher.NewNewsPublishedEvent -= HandleNewsPublished;
    public void HandleNewsPublished(object obj, Article artical)
    {

        Console.WriteLine($"{Name} received a new news article:");
        Console.WriteLine($"Title: {artical.Title}");
        Console.WriteLine($"Contant: {artical.Content}");
        Console.WriteLine();
    }

}

public class Program
{
    static void Main(string[] args)
    {
        
        NewsPublisher Publisher = new NewsPublisher();

        NewsSubscriber Subscriber1 = new NewsSubscriber("Subscriber 1");
        NewsSubscriber Subscriber2 = new NewsSubscriber("Subscriber 2");

        Subscriber1.Subscribe(Publisher);
        Subscriber2.Subscribe(Publisher);

        Publisher.PublishNews("C#", "Programming Language");
        Publisher.PublishNews("C++", "Programming Language");


        // UnSubscribe Subscriber 1
        Subscriber1.UnSubscribe(Publisher);

        Publisher.PublishNews("Java", "Programming Language");
        Publisher.PublishNews("JavaScripte", "Programming Language");


        // UnSubscribe Subscriber 2
        Subscriber2.UnSubscribe(Publisher);

        Publisher.PublishNews("Final", "Text Message");
    
    }
}
