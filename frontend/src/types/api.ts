export type Project = {
  id: number
  title: string
  slug: string
  description: string
  longDescription: string
  techStack: string[]
  githubUrl?: string | null
  demoUrl?: string | null
  imageUrl?: string | null
  featured: boolean
  orderIndex: number
  createdAt: string
}

export type Skill = {
  id: number
  name: string
  category: string
  iconName: string
  proficiency: number
  orderIndex: number
}

export type Experience = {
  id: number
  company: string
  role: string
  description: string
  startDate: string
  endDate?: string | null
  current: boolean
  techStack: string[]
  orderIndex: number
}

export type BlogPostList = {
  id: number
  title: string
  slug: string
  excerpt: string
  tags: string[]
  coverImageUrl?: string | null
  publishedAt?: string | null
  readingTimeMin: number
}

export type BlogPostDetail = BlogPostList & {
  content: string
  updatedAt: string
}

export type Testimonial = {
  id: number
  name: string
  role: string
  company: string
  avatarUrl?: string | null
  content: string
  rating: number
  orderIndex: number
}
