using System;
using System.Collections.Generic;

namespace PocketGoogle;

public class Indexer : IIndexer
{
	private readonly Dictionary<string, (DocumentMatch First, DocumentMatch Last)> matchesByWord =
		new Dictionary<string, (DocumentMatch First, DocumentMatch Last)>(StringComparer.Ordinal);
	private readonly Dictionary<int, Dictionary<string, DocumentMatch>> wordsByDocument =
		new Dictionary<int, Dictionary<string, DocumentMatch>>();

	public void Add(int id, string documentText)
	{
		ArgumentNullException.ThrowIfNull(documentText);

		var words = new Dictionary<string, DocumentMatch>(StringComparer.Ordinal);
		wordsByDocument.Add(id, words);

		int position = 0;
		while (position < documentText.Length)
		{
			if (IsSeparator(documentText[position]))
			{
				position++;
				continue;
			}

			int start = position++;
			while (position < documentText.Length && !IsSeparator(documentText[position]))
				position++;

			string word = documentText[start..position];
			if (!words.TryGetValue(word, out var match))
			{
				match = AddMatch(word, id);
				words.Add(word, match);
			}

			match.Positions.Add(start);
		}
	}

	public List<int> GetIds(string word)
	{
		var ids = new List<int>();
		if (word is not null && matchesByWord.TryGetValue(word, out var matches))
		{
			for (DocumentMatch? match = matches.First; match is not null; match = match.Next)
				ids.Add(match.Id);
		}

		return ids;
	}

	public List<int> GetPositions(int id, string word)
	{
		return word is not null && wordsByDocument.TryGetValue(id, out var words) &&
			words.TryGetValue(word, out var match)
			? new List<int>(match.Positions)
			: new List<int>();
	}

	public void Remove(int id)
	{
		if (!wordsByDocument.Remove(id, out var words))
			return;

		foreach (var (word, match) in words)
		{
			var previous = match.Previous;
			var next = match.Next;
			if (previous is not null)
				previous.Next = next;
			if (next is not null)
				next.Previous = previous;

			var matches = matchesByWord[word];
			var first = previous is null ? next : matches.First;
			var last = next is null ? previous : matches.Last;
			if (first is null || last is null)
				matchesByWord.Remove(word);
			else
				matchesByWord[word] = (first, last);
		}
	}

	private DocumentMatch AddMatch(string word, int id)
	{
		var match = new DocumentMatch(id);
		if (matchesByWord.TryGetValue(word, out var matches))
		{
			match.Previous = matches.Last;
			matches.Last.Next = match;
			matchesByWord[word] = (matches.First, match);
		}
		else
		{
			matchesByWord.Add(word, (match, match));
		}

		return match;
	}

	private static bool IsSeparator(char character)
	{
		return character is ' ' or '.' or ',' or '!' or '?' or ':' or '-' or '\r' or '\n';
	}
}

public class DocumentMatch
{
	public DocumentMatch(int id)
	{
		Id = id;
	}

	public int Id { get; }
	public List<int> Positions { get; } = new List<int>();
	public DocumentMatch? Previous { get; set; }
	public DocumentMatch? Next { get; set; }
}
