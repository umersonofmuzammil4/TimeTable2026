export interface BaseRow {
  id: string
  serialNumber: number
}

export interface WeekRow extends BaseRow {
  time: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
}

export interface MyTableRow extends WeekRow {
  dayAwayFromHome: string
  specialDay: string
  dontDoThis: string
  notes: string
}

export interface MyTargetRow extends BaseRow {
  targetOfTheDay: string
  targetOfTheWeek: string
  targetOfTheMonth: string
  targetOfTheYear: string
  notes: string
}

export interface ChildrenRow extends BaseRow {
  childrenName: string
  goalOrPurpose: string
  time: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
}

export interface StudentRow extends BaseRow {
  schoolName: string
  className: string
  period: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
}

export interface ClassRow extends BaseRow {
  startTime: string
  endTime: string
  period: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
  notes: string
}

export interface ClassDnBRow extends BaseRow {
  departmentName: string
  educationSystem: string
  programOrCourse: string
  semesterOrTerm: string
  availableTimesAndDays: string
}

export interface TeacherRow extends BaseRow {
  teacherName: string
  availableTimesAndDays: string
  notes: string
}

export interface PrincipleRow extends BaseRow {
  date: string
  period: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
}

export interface PrincipleBIRow extends BaseRow {
  departmentName: string
  academicLevel: string
  totalClasses: string
  totalTeachers: string
  upcomingEvent: string
  notice: string
}

export interface OwnerBIRow extends BaseRow {
  institutionName: string
  location: string
  totalTeachers: string
  totalStudents: string
  totalWorkers: string
  totalDepartments: string
  totalClasses: string
  totalCourses: string
  totalRevenue: string
}

export interface OwnerUCRow extends BaseRow {
  date: string
  day: string
  upcomingEvents: string
  notice: string
}

export interface OwnerDRow extends BaseRow {
  institutionName: string
  teacherName: string
  studentName: string
  teacherDetails: string
  workerName: string
  workerDetails: string
  notes: string
}

export interface PrayRow extends BaseRow {
  time: string
  prayerTime: string
  timeToGoForPrayer: string
  nameOfThePrayer: string
  nameOfTheDay: string
  nameOfTheMonth: string
  notes: string
}

export interface ShopRow extends BaseRow {
  yourName: string
  shopName: string
  time: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
  notes: string
}

export interface CustomerRow extends BaseRow {
  customerName: string
  customerType: string
  customerContactNumber: string
  notes: string
}

export interface PartnerRow extends BaseRow {
  partnerId: string
  partnerName: string
  partnerAddress: string
  partnerContactNumber: string
  days: string
  notes: string
}

export interface BusinessRow extends BaseRow {
  date: string
  time: string
  day: string
  businessTitle: string
  partnerOrCustomer: string
  location: string
  notes: string
  todaySummary: string
  upcomingReminders: string
}

export interface RelativeRow extends BaseRow {
  name: string
  relationship: string
  goalOrPurpose: string
  time: string
  monday: string
  tuesday: string
  wednesday: string
  thursday: string
  friday: string
  saturday: string
  sunday: string
  message: string
}

export interface TravelRow extends BaseRow {
  toCity: string
  fromCity: string
  departureTime: string
  departureDate: string
  arrivalTime: string
  arrivalDate: string
  transportType: string
}

export interface TravelNoteRow extends BaseRow {
  time: string
  day: string
  notesToDo: string
}

export interface LifePlanningDoc {
  id: string
  html: string
  updatedAt: number
}

export const DAYS = [
  'monday',
  'tuesday',
  'wednesday',
  'thursday',
  'friday',
  'saturday',
  'sunday',
] as const

export type DayName = (typeof DAYS)[number]
