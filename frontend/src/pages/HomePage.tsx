import { Helmet } from 'react-helmet-async'
import { About } from '../components/sections/About'
import { Contact } from '../components/sections/Contact'
import { Experience } from '../components/sections/Experience'
import { Hero } from '../components/sections/Hero'
import { ProjectsSection } from '../components/sections/ProjectsSection'
import { Skills } from '../components/sections/Skills'
import { Testimonials } from '../components/sections/Testimonials'

const jsonLd = {
  '@context': 'https://schema.org',
  '@type': 'Person',
  name: 'Alex Developer',
  jobTitle: 'Full Stack Developer',
  url: typeof window !== 'undefined' ? window.location.origin : '',
}

export function HomePage() {
  return (
    <>
      <Helmet>
        <title>Portfolio — Full Stack Senior</title>
        <meta name="description" content="Portfolio full stack: React, .NET, cloud y producto." />
        <script type="application/ld+json">{JSON.stringify(jsonLd)}</script>
      </Helmet>
      <Hero />
      <About />
      <Skills />
      <ProjectsSection />
      <Experience />
      <Testimonials />
      <Contact />
    </>
  )
}
