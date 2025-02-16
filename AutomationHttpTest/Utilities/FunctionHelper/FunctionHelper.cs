using System.Data;

namespace AngusHttpTest.Utilities.FunctionHelperSpace
{
    public class FunctionHelper
    {
        DBConnections dBConnections;

        public FunctionHelper(DBConnections dBConnections) => this.dBConnections = dBConnections;

        public string getBetween(string strSource, string strStart, string strEnd)
        {
            if (strSource.Contains(strStart) && strSource.Contains(strEnd))
            {
                int Start, End;
                Start = strSource.IndexOf(strStart, 0) + strStart.Length;
                End = strSource.IndexOf(strEnd, Start);
                return strSource.Substring(Start, End - Start);
            }
            return "";
        }

        public string getBetweenToEnd(string strSource, string strFrom)
        {
            int pFrom = strSource.IndexOf(strFrom) + strFrom.Length;
            int pEnd = strSource.Length;
            return strSource.Substring(pFrom, pEnd - pFrom);

        }

        public string getFilterQuery(dynamic filterParameters)
        {
            string ultimateFilter = "";
            foreach (var filter in filterParameters)
            {
                //If only one filter is provided
                if (filter.Key == "Filter" || filter.Key == "ParamName")
                    ultimateFilter = filter.Value;
                if (filter.Key == "Value" || filter.Key == "ParamValue")
                {
                    ultimateFilter = (ultimateFilter != "") ? ultimateFilter + "=" + filter.Value : "";
                    break;
                }

                if (filter.Value != "")
                {
                    if (filter.Value == "today EOD")
                        ultimateFilter = (ultimateFilter == "") ? filter.Key + "=" + DateTime.Now.ToString("yyyy-MM-dd") + "T23:59:59" : ultimateFilter + "&" + filter.Key + "=" + DateTime.Now.ToString("yyyy-MM-dd") + "T23:59:59";
                    else if (filter.Value == "2 years ago")
                        ultimateFilter = (ultimateFilter == "") ? filter.Key + "=" + DateTime.Now.AddYears(-2).ToString("yyyy-MM-dd") + "T00:00:00" : ultimateFilter + "&" + filter.Key + "=" + DateTime.Now.AddYears(-2).ToString("yyyy-MM-dd") + "T00:00:00";
                    else if (filter.Value == "tomorrow")
                        ultimateFilter = (ultimateFilter == "") ? filter.Key + "=" + DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") + "T00:00:00" : ultimateFilter + "&" + filter.Key + "=" + DateTime.Now.AddDays(1).ToString("yyyy-MM-dd") + "T00:00:00";
                    else if (filter.Key != "Filter" && filter.Key != "ParamName")
                        ultimateFilter = (ultimateFilter == "") ? ultimateFilter = filter.Key + "=" + filter.Value : ultimateFilter + "&" + filter.Key + "=" + filter.Value;
                }
            }
            ultimateFilter = (ultimateFilter != "") ? "?" + ultimateFilter : "";
            return ultimateFilter;
        }

        public string getDate(string requiredCompletionDateTime)
        {
            switch (requiredCompletionDateTime)
            {
                case "currentDate":
                    return DateTime.Now.ToString("yyyy-MM-ddTHH:mm:00");
                case "futureDate":
                    return DateTime.Now.AddDays(3).ToString("yyyy-MM-ddTHH:mm:00");
                case "pastDate":
                    return DateTime.Now.AddDays(-3).ToString("yyyy-MM-ddTHH:mm:00");
                default:
                    return "Unknown";
            }
        }

        public DateTime setReservationDate(string requiredDateTime)
        {
            switch (requiredDateTime)
            {
                case "today":
                    return DateTime.Now.AddHours(1);//.ToString("yyyy-MM-ddTHH:00:00.000Z");
                case "tomorrow":
                    return DateTime.Now.AddDays(1);
                default:
                    throw new Exception("Unknown date");
            }
        }

        public string getTimeStamp()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        public (int Days, int Hours, int Minutes) calculateDaysHoursMinutes(int totalMinutes)
        {
            int minutesPerHour = 60;
            int hoursPerDay = 24;

            int totalHours = totalMinutes / minutesPerHour;
            int days = totalHours / hoursPerDay;
            int remainingHours = totalHours % hoursPerDay;
            int remainingMinutes = totalMinutes % minutesPerHour;

            return (days, remainingHours, remainingMinutes);
        }

        public int CalculateTotalMinutes(int years, int months, int weeks, int days, int hours, int minutes)
        {
            // Constants for time conversion
            int minutesPerHour = 60;
            int hoursPerDay = 24;
            int daysPerWeek = 7;
            int daysPerMonth = 30; // Approximate average days per month
            int daysPerYear = 365; // Approximate average days per year

            // Convert all time units to minutes
            int totalMinutes =
                (years * daysPerYear * hoursPerDay * minutesPerHour) +        // Minutes from years
                (months * daysPerMonth * hoursPerDay * minutesPerHour) +      // Minutes from months
                (weeks * daysPerWeek * hoursPerDay * minutesPerHour) +        // Minutes from weeks
                (days * hoursPerDay * minutesPerHour) +                        // Minutes from days
                (hours * minutesPerHour) +                                     // Minutes from hours
                minutes;                                                         // Add remaining minutes

            return totalMinutes;
        }
    
        public DateTime GetTimeZone(DateTime datetime, int propertyId)
        {
            string sqlQuery = "USE AngusDemo SELECT TimeZoneOffset FROM Property WHERE PropertyId = " + propertyId;
            DataSet result = dBConnections.getDBdata(sqlQuery);
            string offset = result.Tables[0].Rows[0]["TimeZoneOffset"].ToString()!;

            return datetime.AddMinutes(Convert.ToInt32(offset));
        }
    }
}
