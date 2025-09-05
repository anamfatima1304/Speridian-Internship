using LINQQueries;

using var context = new BookStoreContext();
context.Database.EnsureCreated();

var querySyntax = new LINQUsingQuery(context);
var methodSyntax = new LINQUsingMethod(context);

#region Select
Console.WriteLine("Query Syntax:");
querySyntax.DisplayAllBooks();
//querySyntax.SelectBookTitles();
//querySyntax.SelectTitleAndPrice();
//querySyntax.SelectAnonymousBookInfo();

//Console.WriteLine("\nMethod Syntax:");
//methodSyntax.DisplayAllBooks();
//methodSyntax.SelectBookTitles();
//methodSyntax.SelectTitleAndPrice();
//methodSyntax.SelectAnonymousBookInfo();

#endregion

#region OrderBy
// querySyntax.OrderByTitle();
//querySyntax.OrderByPriceDescending();
//querySyntax.OrderByGenreThenTitle();

//methodSyntax.OrderByTitle();
//methodSyntax.OrderByPriceDescending();
//methodSyntax.OrderByGenreThenTitle();

#endregion

#region FilterData
// querySyntax.WherePriceGreaterThan150();
//querySyntax.WherePriceAndGenre();

//methodSyntax.WherePriceGreaterThan150();
//methodSyntax.WherePriceAndGenre();
//methodSyntax.UseExtensionMethod();

#endregion

#region SinglePiece
// querySyntax.UseFirst();
//querySyntax.UseFirstOrDefault();
//querySyntax.UseLast();
//querySyntax.UseLastOrDefault();
//querySyntax.UseSingle();
//querySyntax.UseSingleOrDefault();

//methodSyntax.UseFirst();
//methodSyntax.UseFirstOrDefault();
//methodSyntax.UseLast();
//methodSyntax.UseLastOrDefault();
//methodSyntax.UseSingle();
//methodSyntax.UseSingleOrDefault();
#endregion

#region RetrieveSpecificElements
// querySyntax.UseTake();
//querySyntax.UseSkip();
//querySyntax.UseDistinctGenres();

//methodSyntax.UseTake();
//methodSyntax.UseTakeRange();
//methodSyntax.UseTakeWhile();
//methodSyntax.UseSkip();
//methodSyntax.UseSkipWhile();
//methodSyntax.UseDistinct();
//methodSyntax.UseDistinctBy();
//methodSyntax.UseChunk();
#endregion

#region TypeOfData
//querySyntax.UseAll();
//querySyntax.UseAny();
//querySyntax.UseContains();

//methodSyntax.UseAll();
//methodSyntax.UseAny();
//methodSyntax.UseContains();
//methodSyntax.UseContainsWithComparer();

#endregion

#region DifferenceBetween2Collections
// querySyntax.SequenceEqualIntegers();
//querySyntax.SequenceEqualBooks();
//querySyntax.SequenceEqualWithComparer();
//querySyntax.ExceptIntegers();
//querySyntax.ExceptBooks();
//querySyntax.ExceptWithComparer();
//querySyntax.ExceptBy();
//querySyntax.IntersectIntegers();
//querySyntax.IntersectBooks();
//querySyntax.IntersectWithComparer();
//querySyntax.IntersectBy();

//methodSyntax.SequenceEqualIntegers();
//methodSyntax.SequenceEqualBooks();
//methodSyntax.SequenceEqualWithComparer();
//methodSyntax.ExceptIntegers();
//methodSyntax.ExceptBooks();
//methodSyntax.ExceptWithComparer();
//methodSyntax.ExceptBy();
//methodSyntax.IntersectIntegers();
//methodSyntax.IntersectBooks();
//methodSyntax.IntersectWithComparer();
//methodSyntax.IntersectBy();

#endregion

#region UnionandConcat
// querySyntax.UnionIntegers();
//querySyntax.UnionWithComparer();
//querySyntax.UnionBy();
//querySyntax.ConcatIntegers();
//querySyntax.ConcatBooks();
//querySyntax.ConcatWithComparer();

//methodSyntax.UnionIntegers();
//methodSyntax.UnionWithComparer();
//methodSyntax.UnionBy();
//methodSyntax.ConcatIntegers();
//methodSyntax.ConcatBooks();
//methodSyntax.ConcatWithComparer();

#endregion

#region Joins
//querySyntax.InnerJoin();
//querySyntax.TwoFieldJoin();
//querySyntax.GroupJoin();
//querySyntax.LeftOuterJoin();

//methodSyntax.InnerJoin();
//methodSyntax.TwoFieldJoin();
//methodSyntax.GroupJoin();
//methodSyntax.LeftOuterJoin();
#endregion

#region GroupingQueries
//querySyntax.OrderByAndGroup();
//querySyntax.OrderByUsingGroupKey();
//querySyntax.FilterGroupedData();
//querySyntax.GroupedSubQuery();
//querySyntax.DistinctUsingGroupBy();

//methodSyntax.OrderByAndGroup();
//methodSyntax.OrderByUsingGroupKey();
//methodSyntax.FilterGroupedData();
//methodSyntax.GroupedSubQuery();
//methodSyntax.DistinctUsingGroupBy();

#endregion

#region AggregateClasses
//querySyntax.CountBooks();
//querySyntax.MaxBookPrice();
//querySyntax.MinBookPrice();
//querySyntax.MaxByBook();
//querySyntax.MinByBook();
//querySyntax.AverageBookPrice();
//querySyntax.SumBookPrice();
//querySyntax.SumUsingAggregate();
//querySyntax.CustomAggregateExpression();
//querySyntax.GroupByWithAveragePrice();
//querySyntax.GroupByWithCount();

//methodSyntax.CountBooks();
//methodSyntax.MaxBookPrice();
//methodSyntax.MinBookPrice();
//methodSyntax.MaxByBook();
//methodSyntax.MinByBook();
//methodSyntax.AverageBookPrice();
//methodSyntax.SumBookPrice();
//methodSyntax.SumUsingAggregate();
//methodSyntax.CustomAggregateExpression();
//methodSyntax.GroupByWithAveragePrice();
//methodSyntax.GroupByWithCount();

#endregion

#region Iteration
//querySyntax.ForEachBookTitle();
//querySyntax.ForEachAuthorWithBooks();
//querySyntax.ForEachWithCustomLogic();
#endregion

#region DeferredExecution
//methodSyntax.DemonstrateDeferredExecution();
//methodSyntax.DemonstrateWhereTakeWithForeach();
//methodSyntax.UseFilterSimple();
//methodSyntax.UseFilterSimpleYield();
//// Ordered By is a non streaming operation
#endregion