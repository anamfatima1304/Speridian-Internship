export interface Doctor {
  id: number;
  name: string;
  specialty: string;
  experience: string;
  education: string;
  image: string;
  rating: number;
  availableDays: string[];
  shortBio: string;
  consultationFee: string;
}