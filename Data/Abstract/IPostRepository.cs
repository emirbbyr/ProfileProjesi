using BlogApp.Entity;

namespace BlogApp.Data.Abstract
// Abstract → soyut yapılar (interface'ler burada tutulur)
{
    public interface IPostRepository //interfaceler isimlendirirken I ile başlamalı.
    {
        IQueryable<Post> Posts { get; } //Queryable bir liste türüdür. Ben Context üzerinden bütün postları aldığım zaman ekstra filtrelemeye devam edebilmeye yarar.
        void CreatePost(Post post);
        void EditPost(Post post);
        void EditPost(Post post , int[] tagIds);


    }
    // interfaceler sanal yapılardır.  Bunları Concrete klasötü içinde gerçek birer metoda dönüştüreceğiz.
}
