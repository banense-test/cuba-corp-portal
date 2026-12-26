using CubaCorpPortal.Platform;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// The invariants that survive a race are indexes of the store, not checks in the caller
/// (SAD ADR: invariants that survive a race live in the store). These tests read the
/// baseline schema V001__baseline.sql and assert each one is there.
/// </summary>
public class SchemaInvariantTests
{
    private static string Schema => BaselineSchema.Load();

    [Fact]
    public void The_baseline_schema_declares_the_four_stored_records()
    {
        Assert.Contains("CREATE TABLE IF NOT EXISTS clocking_record", Schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS audit_record", Schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS news_item", Schema);
        Assert.Contains("CREATE TABLE IF NOT EXISTS worker_category_link", Schema);
    }

    [Fact]
    public void The_press_key_is_a_unique_index_on_employee_date_and_press()
    {
        Assert.Contains("ux_clocking_press", Schema);
        Assert.Contains("ON clocking_record (ad_user_id, work_date, press_id) WHERE press_id IS NOT NULL", Schema);
    }

    [Fact]
    public void The_day_pair_is_held_by_two_partial_unique_indexes()
    {
        Assert.Contains("ux_clocking_day_open", Schema);
        Assert.Contains("ux_clocking_day_complete", Schema);
        Assert.Contains("WHERE source = 'Employee' AND clock_out_utc IS NULL", Schema);
        Assert.Contains("WHERE source = 'Employee' AND clock_out_utc IS NOT NULL", Schema);
    }

    [Fact]
    public void At_most_one_news_item_can_hold_the_featured_flag()
    {
        Assert.Contains("ux_news_featured", Schema);
        Assert.Contains("ON news_item (is_featured) WHERE is_featured = true", Schema);
    }

    [Fact]
    public void The_worker_category_link_is_two_columns_and_nothing_else()
    {
        var start = Schema.IndexOf("CREATE TABLE IF NOT EXISTS worker_category_link", StringComparison.Ordinal);
        var end = Schema.IndexOf("COMMIT;", start, StringComparison.Ordinal);
        var table = Schema[start..end];

        Assert.Contains("ad_user_id text NOT NULL", table);
        Assert.Contains("category   text NOT NULL", table);
        Assert.DoesNotContain("name", table, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("email", table, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("department", table, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void The_four_worker_categories_are_a_closed_list_in_the_store()
    {
        Assert.Contains("CHECK (category IN ('Full-time','Part-time','Contractor','Intern'))", Schema);
    }

    [Fact]
    public void The_news_state_is_closed_and_a_featured_item_is_always_published()
    {
        Assert.Contains("CHECK (state IN ('Published','Unpublished'))", Schema);
        Assert.Contains("CHECK (is_featured = false OR state = 'Published')", Schema);
    }

    [Fact]
    public void Only_a_clocking_row_can_carry_a_previous_value_and_a_reason()
    {
        Assert.Contains("CHECK (previous_value IS NULL OR audited_type = 'Clocking')", Schema);
        Assert.Contains("CHECK (reason IS NULL OR audited_type = 'Clocking')", Schema);
    }

    [Fact]
    public void A_pair_can_never_close_before_it_opens()
    {
        Assert.Contains("CHECK (clock_out_utc IS NULL OR clock_out_utc > clock_in_utc)", Schema);
    }
}
