using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using CarWashSystem.Models; // For Promotion, CustomerSegment, CustomerSegmentCustomer
using CarWashSystem.Models.ViewModels; // Not directly used in DAL, but useful to know context
using System.Linq; // For .Distinct()

namespace CarWashSystem.Models.DAL
{
    public class MarketingDAL
    {
        private string connectionString;

        public MarketingDAL()
        {
            connectionString = ConfigurationManager.ConnectionStrings["CarWashDb"].ConnectionString;
        }

        // --- Promotion Operations ---

        public List<Promotion> GetAllPromotions()
        {
            List<Promotion> promotions = new List<Promotion>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT PromotionId, CampaignName, PromotionCode, DiscountType, DiscountValue,
                           ApplicableServiceId, MinimumAmount, StartDate, EndDate, IsActive,
                           UsageLimit, PerCustomerLimit, CreatedDate, Notes
                    FROM Promotions ORDER BY StartDate DESC, CampaignName ASC";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    promotions.Add(new Promotion
                    {
                        PromotionId = Convert.ToInt32(reader["PromotionId"]),
                        CampaignName = reader["CampaignName"].ToString(),
                        PromotionCode = reader["PromotionCode"] == DBNull.Value ? null : reader["PromotionCode"].ToString(),
                        DiscountType = reader["DiscountType"].ToString(),
                        DiscountValue = Convert.ToDecimal(reader["DiscountValue"]),
                        ApplicableServiceId = reader["ApplicableServiceId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ApplicableServiceId"]),
                        MinimumAmount = reader["MinimumAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["MinimumAmount"]),
                        StartDate = Convert.ToDateTime(reader["StartDate"]),
                        EndDate = Convert.ToDateTime(reader["EndDate"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        UsageLimit = reader["UsageLimit"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UsageLimit"]),
                        PerCustomerLimit = reader["PerCustomerLimit"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PerCustomerLimit"]),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString()
                    });
                }
                reader.Close();
            }
            return promotions;
        }

        public Promotion GetPromotionById(int promotionId)
        {
            Promotion promotion = null;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT PromotionId, CampaignName, PromotionCode, DiscountType, DiscountValue,
                           ApplicableServiceId, MinimumAmount, StartDate, EndDate, IsActive,
                           UsageLimit, PerCustomerLimit, CreatedDate, Notes
                    FROM Promotions WHERE PromotionId = @PromotionId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PromotionId", promotionId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    promotion = new Promotion
                    {
                        PromotionId = Convert.ToInt32(reader["PromotionId"]),
                        CampaignName = reader["CampaignName"].ToString(),
                        PromotionCode = reader["PromotionCode"] == DBNull.Value ? null : reader["PromotionCode"].ToString(),
                        DiscountType = reader["DiscountType"].ToString(),
                        DiscountValue = Convert.ToDecimal(reader["DiscountValue"]),
                        ApplicableServiceId = reader["ApplicableServiceId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ApplicableServiceId"]),
                        MinimumAmount = reader["MinimumAmount"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["MinimumAmount"]),
                        StartDate = Convert.ToDateTime(reader["StartDate"]),
                        EndDate = Convert.ToDateTime(reader["EndDate"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                        UsageLimit = reader["UsageLimit"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UsageLimit"]),
                        PerCustomerLimit = reader["PerCustomerLimit"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PerCustomerLimit"]),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString()
                    };
                }
                reader.Close();
            }
            return promotion;
        }

        public bool InsertPromotion(Promotion promotion)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Promotions (CampaignName, PromotionCode, DiscountType, DiscountValue,
                                            ApplicableServiceId, MinimumAmount, StartDate, EndDate,
                                            IsActive, UsageLimit, PerCustomerLimit, Notes)
                    VALUES (@CampaignName, @PromotionCode, @DiscountType, @DiscountValue,
                            @ApplicableServiceId, @MinimumAmount, @StartDate, @EndDate,
                            @IsActive, @UsageLimit, @PerCustomerLimit, @Notes)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CampaignName", promotion.CampaignName);
                cmd.Parameters.AddWithValue("@PromotionCode", (object)promotion.PromotionCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiscountType", promotion.DiscountType);
                cmd.Parameters.AddWithValue("@DiscountValue", promotion.DiscountValue);
                cmd.Parameters.AddWithValue("@ApplicableServiceId", (object)promotion.ApplicableServiceId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MinimumAmount", (object)promotion.MinimumAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", promotion.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", promotion.EndDate);
                cmd.Parameters.AddWithValue("@IsActive", promotion.IsActive);
                cmd.Parameters.AddWithValue("@UsageLimit", (object)promotion.UsageLimit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PerCustomerLimit", (object)promotion.PerCustomerLimit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)promotion.Notes ?? DBNull.Value);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool UpdatePromotion(Promotion promotion)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE Promotions SET
                        CampaignName = @CampaignName,
                        PromotionCode = @PromotionCode,
                        DiscountType = @DiscountType,
                        DiscountValue = @DiscountValue,
                        ApplicableServiceId = @ApplicableServiceId,
                        MinimumAmount = @MinimumAmount,
                        StartDate = @StartDate,
                        EndDate = @EndDate,
                        IsActive = @IsActive,
                        UsageLimit = @UsageLimit,
                        PerCustomerLimit = @PerCustomerLimit,
                        Notes = @Notes
                    WHERE PromotionId = @PromotionId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PromotionId", promotion.PromotionId);
                cmd.Parameters.AddWithValue("@CampaignName", promotion.CampaignName);
                cmd.Parameters.AddWithValue("@PromotionCode", (object)promotion.PromotionCode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiscountType", promotion.DiscountType);
                cmd.Parameters.AddWithValue("@DiscountValue", promotion.DiscountValue);
                cmd.Parameters.AddWithValue("@ApplicableServiceId", (object)promotion.ApplicableServiceId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MinimumAmount", (object)promotion.MinimumAmount ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", promotion.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", promotion.EndDate);
                cmd.Parameters.AddWithValue("@IsActive", promotion.IsActive);
                cmd.Parameters.AddWithValue("@UsageLimit", (object)promotion.UsageLimit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PerCustomerLimit", (object)promotion.PerCustomerLimit ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Notes", (object)promotion.Notes ?? DBNull.Value);

                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool DeletePromotion(int promotionId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Promotions WHERE PromotionId = @PromotionId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PromotionId", promotionId);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // --- Customer Segment Operations ---

        public List<CustomerSegment> GetAllCustomerSegments()
        {
            List<CustomerSegment> segments = new List<CustomerSegment>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT SegmentId, SegmentName, Description, CreatedDate FROM CustomerSegments ORDER BY SegmentName";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    segments.Add(new CustomerSegment
                    {
                        SegmentId = Convert.ToInt32(reader["SegmentId"]),
                        SegmentName = reader["SegmentName"].ToString(),
                        Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    });
                }
                reader.Close();
            }
            return segments;
        }

        public CustomerSegment GetCustomerSegmentById(int segmentId)
        {
            CustomerSegment segment = null;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT SegmentId, SegmentName, Description, CreatedDate FROM CustomerSegments WHERE SegmentId = @SegmentId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentId", segmentId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    segment = new CustomerSegment
                    {
                        SegmentId = Convert.ToInt32(reader["SegmentId"]),
                        SegmentName = reader["SegmentName"].ToString(),
                        Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                        CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                    };
                }
                reader.Close();

                // If segment found, also get the customers associated with it
                if (segment != null)
                {
                    segment.SegmentCustomers = GetCustomersInSegment(segmentId);
                }
            }
            return segment;
        }

        public bool InsertCustomerSegment(CustomerSegment segment)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO CustomerSegments (SegmentName, Description) VALUES (@SegmentName, @Description)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentName", segment.SegmentName);
                cmd.Parameters.AddWithValue("@Description", (object)segment.Description ?? DBNull.Value);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool UpdateCustomerSegment(CustomerSegment segment)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE CustomerSegments SET SegmentName = @SegmentName, Description = @Description WHERE SegmentId = @SegmentId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentId", segment.SegmentId);
                cmd.Parameters.AddWithValue("@SegmentName", segment.SegmentName);
                cmd.Parameters.AddWithValue("@Description", (object)segment.Description ?? DBNull.Value);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool DeleteCustomerSegment(int segmentId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // First, remove associations in the junction table to maintain referential integrity
                string deleteAssociationsQuery = "DELETE FROM CustomerSegmentCustomers WHERE SegmentId = @SegmentId";
                SqlCommand cmdAssociations = new SqlCommand(deleteAssociationsQuery, con);
                cmdAssociations.Parameters.AddWithValue("@SegmentId", segmentId);
                con.Open();
                cmdAssociations.ExecuteNonQuery(); // Execute to clear associations

                // Then, delete the segment itself
                string deleteSegmentQuery = "DELETE FROM CustomerSegments WHERE SegmentId = @SegmentId";
                SqlCommand cmdSegment = new SqlCommand(deleteSegmentQuery, con);
                cmdSegment.Parameters.AddWithValue("@SegmentId", segmentId);
                int rowsAffected = cmdSegment.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // --- Customer Segment <-> Customer Association Operations ---

        // Gets all customers assigned to a specific segment
        public List<Customer> GetCustomersInSegment(int segmentId)
        {
            List<Customer> customers = new List<Customer>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT c.Id, c.FirstName, c.LastName, c.Email, c.PhoneNumber -- Assuming 'Customers' table columns
                    FROM Customers c
                    INNER JOIN CustomerSegmentCustomers csc ON c.Id = csc.CustomerId
                    WHERE csc.SegmentId = @SegmentId
                    ORDER BY c.LastName, c.FirstName";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentId", segmentId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    customers.Add(new Customer
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Email = reader["Email"].ToString(),
                        PhoneNumber = reader["PhoneNumber"] == DBNull.Value ? null : reader["PhoneNumber"].ToString()
                    });
                }
                reader.Close();
            }
            return customers;
        }

        // Gets all customers NOT assigned to a specific segment
        public List<Customer> GetCustomersNotInSegment(int segmentId)
        {
            List<Customer> customers = new List<Customer>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT Id, FirstName, LastName, Email, PhoneNumber
                    FROM Customers
                    WHERE Id NOT IN (SELECT CustomerId FROM CustomerSegmentCustomers WHERE SegmentId = @SegmentId)
                    ORDER BY LastName, FirstName";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentId", segmentId);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    customers.Add(new Customer
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FirstName = reader["FirstName"].ToString(),
                        LastName = reader["LastName"].ToString(),
                        Email = reader["Email"].ToString(),
                        PhoneNumber = reader["PhoneNumber"] == DBNull.Value ? null : reader["PhoneNumber"].ToString()
                    });
                }
                reader.Close();
            }
            return customers;
        }

        public bool AddCustomerToSegment(int segmentId, int customerId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO CustomerSegmentCustomers (SegmentId, CustomerId) VALUES (@SegmentId, @CustomerId)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentId", segmentId);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                con.Open();
                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    // Handle duplicate entry if primary key (SegmentId, CustomerId) is violated
                    if (ex.Number == 2627) // Primary key violation error code for SQL Server
                    {
                        return false; // Customer is already in this segment
                    }
                    throw; // Re-throw other exceptions
                }
            }
        }

        public bool RemoveCustomerFromSegment(int segmentId, int customerId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM CustomerSegmentCustomers WHERE SegmentId = @SegmentId AND CustomerId = @CustomerId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SegmentId", segmentId);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // --- Newsletter/Offer Recipients ---

        public List<string> GetCustomerEmailsForNewsletter(bool sendToAll, List<int> segmentIds)
        {
            List<string> emails = new List<string>();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query;
                SqlCommand cmd;

                if (sendToAll)
                {
                    // Get all active customers with a valid email
                    query = "SELECT Email FROM Customers WHERE IsActive = 1 AND Email IS NOT NULL AND Email != ''";
                    cmd = new SqlCommand(query, con);
                }
                else if (segmentIds != null && segmentIds.Any())
                {
                    // Get distinct emails for customers in the selected segments
                    // For SQL Server 2016+, you can use STRING_SPLIT. For older versions, build the IN clause.
                    // This example builds an IN clause which is compatible with older versions.
                    string segmentIdList = string.Join(",", segmentIds);
                    query = $@"
                        SELECT DISTINCT c.Email
                        FROM Customers c
                        INNER JOIN CustomerSegmentCustomers csc ON c.Id = csc.CustomerId
                        WHERE csc.SegmentId IN ({segmentIdList})
                          AND c.IsActive = 1
                          AND c.Email IS NOT NULL
                          AND c.Email != ''";
                    cmd = new SqlCommand(query, con);
                }
                else
                {
                    return emails; // No criteria selected, return empty list
                }

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    emails.Add(reader["Email"].ToString());
                }
                reader.Close();
            }
            // Ensure distinct emails in case a customer is assigned to multiple selected segments
            return emails.Distinct().ToList();
        }
    }
}