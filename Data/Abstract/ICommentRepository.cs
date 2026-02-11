using BlogApp.Entity;

namespace BlogApp.Data.Abstract
// Abstract → soyut yapılar (interface'ler burada tutulur)
{
    public interface ICommentRepository //interfaceler isimlendirirken I ile başlamalı.
    {
        IQueryable<Comment> Comments { get; } //Queryable bir liste türüdür. Ben Context üzerinden bütün postları aldığım zaman ekstra filtrelemeye devam edebilmeye yarar.
        void CreateComment(Comment comment);
    }
    // interfaceler sanal yapılardır.  Bunları Concrete klasötü içinde gerçek birer metoda dönüştüreceğiz.
}
