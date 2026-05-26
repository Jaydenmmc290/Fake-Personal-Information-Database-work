using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Databasework.Models
{
    /// <summary>
    /// Data Transfer Object for exporting Person data
    /// Simplified version without EF attributes
    /// </summary>
    public class PersonExportDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Birthday { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
    }

    /// <summary>
    /// Wrapper class for XML serialization of People collection
    /// </summary>
    [XmlRoot("PeopleExport")]
    public class PeopleExportWrapper
    {
        [XmlElement("Person")]
        public List<PersonExportDto> People { get; set; }

        [XmlAttribute("ExportDate")]
        public string ExportDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        [XmlAttribute("TotalRecords")]
        public int TotalRecords => People?.Count ?? 0;
    }
}