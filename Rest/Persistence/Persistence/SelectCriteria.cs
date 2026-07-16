using System;
using System.Collections;

namespace Persistence;

public class SelectCriteria
{
	public enum Joins
	{
		none,
		and,
		or
	}

	public enum Operators
	{
		Equal,
		NotEqual,
		GreaterThan,
		LessThan,
		GreaterEqualThan,
		LessEqualThan,
		SortByDesc,
		SortByAsce
	}

	private struct Criteria
	{
		public Joins PreviousJoin;

		public string Field;

		public Operators Operator;

		public object Value;
	}

	private readonly ArrayList criteriaList = new ArrayList();

	public void AddCriteria(string field, Operators oper)
	{
		AddCriteria(Joins.none, field, oper, null);
	}

	public void AddCriteria(string field, Operators oper, object value)
	{
		if (criteriaList.Count > 0)
		{
			AddCriteria(Joins.and, field, oper, value);
		}
		else
		{
			AddCriteria(Joins.none, field, oper, value);
		}
	}

	public void AddCriteria(Joins join, string field, Operators oper, object value)
	{
		Criteria c = default(Criteria);
		if (criteriaList.Count == 0)
		{
			c.PreviousJoin = Joins.none;
		}
		else
		{
			c.PreviousJoin = join;
		}
		c.Field = field;
		c.Operator = oper;
		c.Value = value;
		criteriaList.Add(c);
	}

	public override string ToString()
	{
		string clause = "";
		string join = "";
		string oper = "";
		bool addWhere = false;
		foreach (Criteria c in criteriaList)
		{
			switch (c.PreviousJoin)
			{
			case Joins.and:
				join = "AND";
				break;
			case Joins.or:
				join = "OR";
				break;
			}
			switch (c.Operator)
			{
			case Operators.Equal:
				oper = "=";
				addWhere = true;
				break;
			case Operators.NotEqual:
				oper = "!=";
				addWhere = true;
				break;
			case Operators.GreaterThan:
				oper = ">";
				addWhere = true;
				break;
			case Operators.LessThan:
				oper = "<";
				addWhere = true;
				break;
			case Operators.GreaterEqualThan:
				oper = ">=";
				addWhere = true;
				break;
			case Operators.LessEqualThan:
				oper = "<=";
				addWhere = true;
				break;
			case Operators.SortByDesc:
				oper = "order by";
				break;
			case Operators.SortByAsce:
				oper = "order by";
				break;
			}
			clause = ((c.Value == null) ? ((c.Operator != Operators.SortByDesc) ? ((c.Operator != Operators.SortByAsce) ? (clause + $" {join} {c.Field} " + " is null") : (clause + $" {oper} {c.Field} " + " asc")) : (clause + $" {oper} {c.Field} " + " desc")) : ((!(c.Value.GetType() == typeof(string)) && !(c.Value.GetType() == typeof(Guid))) ? ((!(c.Value.GetType() == typeof(DateTime))) ? (clause + string.Format(SaveLocalization.SAVED_CULTURE, " {0} {1} {2} {3} ", join, c.Field, oper, c.Value)) : (clause + $" {join} {c.Field} {oper} '{c.Value:yyyy-MM-dd HH:mm:ss}' ")) : (clause + $" {join} {c.Field} {oper} '{c.Value}' ")));
		}
		if (addWhere)
		{
			clause = " where " + clause;
		}
		return clause;
	}
}
