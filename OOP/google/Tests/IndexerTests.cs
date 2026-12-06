using System;
using NUnit.Framework;

namespace PocketGoogle.Tests;

[TestFixture]
public class IndexerTests
{
	[Test]
	public void Add_WhenTextHasSeparators_ReturnsOriginalWordPositions()
	{
		var indexer = new Indexer();
		indexer.Add(7, " word.word,word!word?word:word-word\rword\nword");

		Assert.That(indexer.GetPositions(7, "word"), Is.EqualTo(new[] { 1, 6, 11, 16, 21, 26, 31, 36, 41 }));
		Assert.That(indexer.GetIds("word"), Is.EqualTo(new[] { 7 }));
		Assert.That(indexer.GetIds("Word"), Is.Empty);
		Assert.That(indexer.GetIds(string.Empty), Is.Empty);
	}

	[Test]
	public void Remove_WhenWordIsShared_KeepsOtherDocumentsSearchable()
	{
		var indexer = new Indexer();
		indexer.Add(3, "common only");
		indexer.Add(7, "common common");
		indexer.Add(9, "...");

		Assert.That(indexer.GetIds("common"), Is.EqualTo(new[] { 3, 7 }));

		indexer.Remove(3);
		indexer.Remove(3);
		indexer.Remove(9);

		Assert.That(indexer.GetIds("common"), Is.EqualTo(new[] { 7 }));
		Assert.That(indexer.GetPositions(7, "common"), Is.EqualTo(new[] { 0, 7 }));
		Assert.That(indexer.GetIds("only"), Is.Empty);
		Assert.That(indexer.GetPositions(3, "common"), Is.Empty);

		indexer.Remove(7);
		Assert.That(indexer.GetIds("common"), Is.Empty);
		indexer.Add(7, "new common");
		Assert.That(indexer.GetPositions(7, "common"), Is.EqualTo(new[] { 4 }));
	}

	[Test]
	public void GetIds_AfterRemove_ReturnsRemainingIdsInOriginalOrder()
	{
		var indexer = new Indexer();
		indexer.Add(0, "A B C");
		indexer.Add(1, "B C");
		indexer.Add(2, "A C A C");
		indexer.Add(3, "F, f ff");

		indexer.Remove(0);

		Assert.That(indexer.GetIds("C"), Is.EqualTo(new[] { 1, 2 }));
		Assert.That(indexer.GetPositions(2, "C"), Is.EqualTo(new[] { 2, 6 }));
	}

	[Test]
	public void GetIds_AfterRemovingMiddleAndLastDocument_PreservesInsertionOrder()
	{
		var indexer = new Indexer();
		indexer.Add(30, "word");
		indexer.Add(10, "word");
		indexer.Add(20, "word");

		indexer.Remove(10);
		Assert.That(indexer.GetIds("word"), Is.EqualTo(new[] { 30, 20 }));

		indexer.Remove(20);
		indexer.Add(10, "word");
		Assert.That(indexer.GetIds("word"), Is.EqualTo(new[] { 30, 10 }));
	}

	[Test]
	public void GetResults_WhenCallerClearsThem_LeavesIndexIntact()
	{
		var indexer = new Indexer();
		indexer.Add(3, "one one");

		indexer.GetIds("one").Clear();
		indexer.GetPositions(3, "one").Clear();

		Assert.That(indexer.GetIds("one"), Is.EqualTo(new[] { 3 }));
		Assert.That(indexer.GetPositions(3, "one"), Is.EqualTo(new[] { 0, 4 }));
	}

	[Test]
	public void Add_WhenIdAlreadyExists_PreservesIndexedDocument()
	{
		var indexer = new Indexer();
		indexer.Add(3, "first");

		Assert.Throws<ArgumentException>(() => indexer.Add(3, "second"));
		Assert.That(indexer.GetIds("first"), Is.EqualTo(new[] { 3 }));
		Assert.That(indexer.GetIds("second"), Is.Empty);
	}
}
